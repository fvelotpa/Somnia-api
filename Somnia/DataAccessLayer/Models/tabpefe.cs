using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codpefe")]
[Table("tabpefe")]
public partial class tabpefe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpefe { get; set; }

    /// <summary>
    /// Descrizione (non gestita)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_despefe { get; set; } = null!;

    /// <summary>
    /// Genera fattura elettronica da magazzino (N = no, S = genera fatt. elettronica, F = genera anche file xml, I = invia file)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flgenmaga { get; set; } = null!;

    /// <summary>
    /// Estrai dati stabile organizzazione cliente/fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ckstbor { get; set; } = null!;

    /// <summary>
    /// Estrai dati rappresentante fiscale cliente/fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ckrf { get; set; } = null!;

    /// <summary>
    /// Estrai dati riferiti al trasporto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cktrasp { get; set; } = null!;

    /// <summary>
    /// Estrai dati lotto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cklotto { get; set; } = null!;

    /// <summary>
    /// Estrai dati matricole
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ckmatr { get; set; } = null!;

    /// <summary>
    /// Estrai dati commessa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ckcommeca { get; set; } = null!;

    /// <summary>
    /// Allega PDF del documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ckallegato { get; set; } = null!;

    /// <summary>
    /// E-mail trasmittente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_trcontmail { get; set; }

    /// <summary>
    /// Regime fiscale predefinito
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_regfiscfe { get; set; } = null!;

    /// <summary>
    /// Integrazione con DocEasy abilitata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_deabilitato { get; set; } = null!;

    /// <summary>
    /// User DocEasy
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_deuser { get; set; }

    /// <summary>
    /// Password DocEasy
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_depwd { get; set; }

    /// <summary>
    /// ID ultimo documento scaricato da Doceasy
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_delastidric { get; set; }

    /// <summary>
    /// Campo libero 1 alfanumerico (1 carattere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filler1 { get; set; } = null!;

    /// <summary>
    /// Campo libero 2 alfanumerico (1 carattere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filler2 { get; set; } = null!;

    /// <summary>
    /// Campo libero 3 alfanumerico (1 carattere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filler3 { get; set; } = null!;

    /// <summary>
    /// Campo libero 4 alfanumerico (1 carattere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filler4 { get; set; } = null!;

    /// <summary>
    /// Campo libero 5 alfanumerico (1 carattere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filler5 { get; set; } = null!;

    /// <summary>
    /// E-mail predefinita SdI (per integrazione tramite PEC)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_emailsdi { get; set; }

    /// <summary>
    /// Indirizzo e-mail generico predefinito a cui inviare i file tramite mail (es: commercialista)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_emailinvio { get; set; }

    /// <summary>
    /// Gestisci formato AssoSoftware
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestas { get; set; } = null!;

    /// <summary>
    /// Riporta note documento S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripnote { get; set; } = null!;

    /// <summary>
    /// Riporta condizioni di vendita S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripcondvend { get; set; } = null!;

    /// <summary>
    /// Allega oggetti OLE delle fattura elettronica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aotipofe { get; set; } = null!;

    /// <summary>
    /// Tipo riferimento ordine (non PA) per sezione DATI ORDINE
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiporiford { get; set; } = null!;

    /// <summary>
    /// Forzare l&apos;installazione degli aggiornamenti anche sugli altri client
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aggclient { get; set; } = null!;

    /// <summary>
    /// Riporta codice articolo (N = non esporre, S=riporta negli altri dati gestionali, C = riporta nel codice articolo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripcodart { get; set; } = null!;

    /// <summary>
    /// Crea cliente in fase di importazione XML
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_creaclie { get; set; } = null!;

    /// <summary>
    /// Crea fornitore in fase di importazione XML
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_forn { get; set; } = null!;

    /// <summary>
    /// Mastro predefinito per creazione clienti in fase d&apos;importazione XML
    /// </summary>
    public int tb_mastroclie { get; set; }

    /// <summary>
    /// Mastro predefinito per creazione fornitori in fase d&apos;importazione XML
    /// </summary>
    public int tb_mastroforn { get; set; }

    /// <summary>
    /// Autocollega codice articolo/codice iva/contropartita in importazione XML/P7M
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_collcodart { get; set; } = null!;

    /// <summary>
    /// Apikey per login DocEasy
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_deapikey { get; set; }

    /// <summary>
    /// Apisecret per login DocEasy
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_deapisecret { get; set; }

    /// <summary>
    /// Usa API Key per accesso a DocEasy (S = usa sempre api key, N = usa username e pwd, A = usa api key solo se valorizzate)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_deusaapi { get; set; } = null!;

    /// <summary>
    /// Integrazione per download fatture ricevute (S= sia docEasy che PEC, P = solo PEC, D = solo DocEasy)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defattric { get; set; } = null!;

    /// <summary>
    /// Hub 3: user
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_hub3user { get; set; }

    /// <summary>
    /// Hub 3: password
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_hub3pwd { get; set; }

    /// <summary>
    /// Hub 3: user 2
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_hub3user1 { get; set; }

    /// <summary>
    /// Hub 3: password 2
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_hub3pwd1 { get; set; }

    /// <summary>
    /// Hub 3: ultimo documento scaricato
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_hub3lastidric { get; set; }

    /// <summary>
    /// estrazione docomenti emessi da magazzino: tipi bolle/fatture da non trattare, separati da &apos;;&apos;
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_tpbfnoelab { get; set; }

    /// <summary>
    /// directory dove salvare i file .xml emessi o scaricati (deve essere un ercordo &quot;\\&quot;)
    /// </summary>
    [StringLength(256)]
    public string? tb_filexmldir { get; set; }

    /// <summary>
    /// (S/N) in BNFECONS mostra la voce di menu per estrarre da doc. di magazzino fatture immediate ricevute e note accred. immediate ricevute
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_estraidocric { get; set; } = null!;

    /// <summary>
    /// Regime fiscale predefinito per fornitori
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_regfiscforn { get; set; } = null!;

    /// <summary>
    /// Dicitura per imposta di bollo
    /// </summary>
    [StringLength(1000)]
    [Unicode(false)]
    public string tb_dicbollo { get; set; } = null!;

    /// <summary>
    /// Tipi bolla fattura per documenti ricevuti su cui impostare TD20 (separati da &apos;;&apos;)
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_tpbftd20 { get; set; }

    /// <summary>
    /// Estrai i documenti in valuta in euro (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_docvalineuro { get; set; } = null!;

    /// <summary>
    /// Tipo BF che identifica le fatt. da estrarre secondo il tracciato semplificato
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_tpbfsempl { get; set; }

    /// <summary>
    /// Tipo cassa commercialisti
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_tipocassacomm { get; set; } = null!;

    /// <summary>
    /// Tipo cassa Enasarco
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_tipocassaenas { get; set; } = null!;

    /// <summary>
    /// Riporta note conto S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripnotecf { get; set; } = null!;

    /// <summary>
    /// Riporta note consegna S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripnotecons { get; set; } = null!;

    /// <summary>
    /// Riporta note fattura S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripnotefat { get; set; } = null!;

    /// <summary>
    /// Tipi BF che identificano doc. ricevuti che vengono emessi per conto di soggetti esonerati
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_tpbfdocricinvia { get; set; }

    /// <summary>
    /// Estrai dati convenzione, contratto, ricezione, fase SAL dall&apos;appalto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_altridatiappa { get; set; } = null!;

    /// <summary>
    /// User per accesso Agenzia delle Entrate
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_adeuser { get; set; }

    /// <summary>
    /// Password per accesso Agenzia delle Entrate
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_adepw { get; set; }

    /// <summary>
    /// PIN per accesso Agenzia delle Entrate
    /// </summary>
    [StringLength(256)]
    [Unicode(false)]
    public string? tb_adepin { get; set; }

    /// <summary>
    /// Rileva la &apos;data consegna&apos; delle fatture dal sito dell&apos;&apos;Agenzia delle Entrate
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_adeusadatcons { get; set; } = null!;

    /// <summary>
    /// Tipo ritenuta per dati Enasarco
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_tiporitenas { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string tb_verstracciato { get; set; } = null!;

    /// <summary>
    /// Estrai dati destinazione merce (resa)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ckindirmerce { get; set; } = null!;

    /// <summary>
    /// Prima riga per TD17 creati da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_riga1_td17 { get; set; }

    /// <summary>
    /// Prima riga per TD18 creati da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_riga1_td18 { get; set; }

    /// <summary>
    /// Prima riga per TD19 creati da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_riga1_td19 { get; set; }

    /// <summary>
    /// Prima riga per TD22 creati da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_riga1_td22 { get; set; }

    /// <summary>
    /// Prima riga per TD23 creati da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_riga1_td23 { get; set; }

    /// <summary>
    /// Prima riga per TD28 creati da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_riga1_td28 { get; set; }

    /// <summary>
    /// Descrizione righe autofatture da prima nota
    /// </summary>
    [Unicode(false)]
    public string? tb_descrautofatt { get; set; }

    /// <summary>
    /// Partita IVA memorizzata in DocEasy
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_depariva { get; set; }

    /// <summary>
    /// Codice fiscale memorizzato in DocEasy
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_decodfis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_estraiconai { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dhnuser { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dhnpwd { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string tb_dhncompany { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dhncodcedente { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dhnurl { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dhnuserport { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dhnpwdport { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tb_dhndtlastric { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_sendmail { get; set; } = null!;

    [Unicode(false)]
    public string? tb_maildest { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipogruppoiva { get; set; } = null!;
}
