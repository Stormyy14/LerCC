using System;
using System.Collections.Generic;
using System.Threading;
using pt.portugal.eid;

namespace LerCC;

public sealed class Leitura
{
    public DateTime Data { get; init; }
    public List<KeyValuePair<CamposCartao.Campo, string>> Valores { get; } = new();
    public byte[] FotografiaPng { get; set; }
}

public sealed class VigilanteLeitores
{
    volatile bool aCorrer;
    Thread thread;

    public void Iniciar()
    {
        aCorrer = true;
        thread = new Thread(Ciclo) { IsBackground = true, Name = "VigilanteLeitores" };
        thread.Start();
    }

    public void Parar()
    {
        aCorrer = false;
        thread?.Join(3000);
    }

    void Ciclo()
    {
        bool sdkIniciado = false;
        bool cartaoLido = false;

        while (aCorrer)
        {
            try
            {
                if (!sdkIniciado)
                {
                    PTEID_ReaderSet.initSDK();
                    sdkIniciado = true;
                }

                PTEID_ReaderSet leitores = PTEID_ReaderSet.instance();
                if (leitores.readerCount() == 0)
                {
                    cartaoLido = false;
                    PTEID_ReaderSet.releaseSDK();
                    sdkIniciado = false;
                }
                else
                {
                    PTEID_ReaderContext leitor = LeitorComCartao(leitores);
                    if (leitor == null)
                    {
                        cartaoLido = false;
                    }
                    else if (!cartaoLido)
                    {
                        cartaoLido = true;
                        LerCartao(leitor);
                    }
                }
            }
            catch (Exception)
            {
                if (sdkIniciado)
                {
                    try { PTEID_ReaderSet.releaseSDK(); } catch { }
                    sdkIniciado = false;
                }
                Thread.Sleep(2000);
            }

            Thread.Sleep(1000);
        }

        if (sdkIniciado)
        {
            try { PTEID_ReaderSet.releaseSDK(); } catch { }
        }
    }

    static PTEID_ReaderContext LeitorComCartao(PTEID_ReaderSet leitores)
    {
        for (uint i = 0; i < leitores.readerCount(); i++)
        {
            PTEID_ReaderContext leitor = leitores.getReaderByNum(i);
            if (leitor.isCardPresent())
            {
                return leitor;
            }
        }
        return null;
    }

    static void LerCartao(PTEID_ReaderContext leitor)
    {
        Configuracao config = Configuracao.Carregar();
        if (config.ErroAoCarregar != null)
        {
            Notificacao.Mostrar("Erro no config.json", config);
        }

        try
        {
            PTEID_EIDCard cartao = leitor.getEIDCard();

            bool modeloNovo = leitor.getCardType() == PTEID_CardType.PTEID_CARDTYPE_IAS5;
            bool semContacto = leitor.getCardContactInterface() == PTEID_CardContactInterface.PTEID_CARD_CONTACTLESS;
            if (modeloNovo && semContacto && !AutenticarComCan(cartao, config))
            {
                return;
            }

            Notificacao.Mostrar("A ler cartão...", config);

            PTEID_EId dados = cartao.getID();
            Leitura leitura = new Leitura { Data = DateTime.Now };
            foreach (string chave in config.Campos)
            {
                CamposCartao.Campo campo = CamposCartao.Obter(chave);
                leitura.Valores.Add(new KeyValuePair<CamposCartao.Campo, string>(campo, (campo.Obter(dados) ?? "").Trim()));
            }

            if (config.GuardarFotografia)
            {
                leitura.FotografiaPng = dados.getPhotoObj().getphoto().GetBytes();
            }

            Exportador.Guardar(leitura, config);
            Notificacao.Mostrar("Leitura concluída com sucesso!", config);
        }
        catch (PTEID_ExNoCardPresent)
        {
            Notificacao.Mostrar("Cartão retirado", config);
        }
        catch (PTEID_ExNoReader)
        {
            Notificacao.Mostrar("Leitor não encontrado", config);
        }
        catch (PTEID_Exception ex)
        {
            Notificacao.Mostrar($"ERRO:\n{ex.GetMessage()}", config);
        }
        catch (Exception ex)
        {
            Notificacao.Mostrar($"ERRO:\n{ex.Message}", config);
        }
    }

    static bool AutenticarComCan(PTEID_EIDCard cartao, Configuracao config)
    {
        for (int tentativa = 1; tentativa <= 3; tentativa++)
        {
            string can = JanelaCan.Pedir(tentativa > 1);
            if (can == null)
            {
                Notificacao.Mostrar("Leitura cancelada", config);
                return false;
            }

            try
            {
                cartao.initPaceAuthentication(can, (uint)can.Length, PTEID_CardPaceSecretType.PTEID_CARD_SECRET_CAN);
                return true;
            }
            catch (PTEID_Exception ex) when (ex.GetError() == pteidlib_dotNet.EIDMW_PACE_ERR_BAD_TOKEN)
            {
            }
        }

        Notificacao.Mostrar("CAN errado", config);
        return false;
    }
}
