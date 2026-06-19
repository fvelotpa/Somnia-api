using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Registratore di Cassa
/// </summary>
[PrimaryKey("tb_codreec", "codditt")]
[Table("tabreec")]
public partial class tabreec
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice registratore di Cassa
    /// </summary>
    [Key]
    public int tb_codreec { get; set; }

    /// <summary>
    /// Descrizione registratore di Cassa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desreec { get; set; }

    /// <summary>
    /// IEDirFile (Percorso fisico sul quale creare il file per WPOS1)
    /// </summary>
    [StringLength(100)]
    public string tb_dirfile { get; set; } = null!;

    /// <summary>
    /// IEScriptTimeOut (Tempo di TimeOut di esecuzione di uno script in millisecondi. Valore -2 = usa quello del motore)
    /// </summary>
    public int tb_timeout { get; set; }

    /// <summary>
    /// IETabellaIN
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_tabellain { get; set; }

    /// <summary>
    /// IETabellaOU
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_tabellaou { get; set; }

    /// <summary>
    /// IEProfilo
    /// </summary>
    public int tb_profilo { get; set; }

    /// <summary>
    /// IEGeneraFileSarema (S= il file WPOS1 viene creato direttamente da programma N=utilizza il profilo di import/export tb_profilo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sagenfile { get; set; } = null!;

    /// <summary>
    /// IEEsponiResto (S= espone nel file dello scontrino anche l&apos;indicazione del resto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_saesresto { get; set; } = null!;

    /// <summary>
    /// IEEsponiValoreNetto (S= su ogni riga viene esposto il valore netto, senza indicazioni di quantità e sconti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_saesvalnet { get; set; } = null!;

    /// <summary>
    /// IEEsponiQtaEPrezzoComeDescrizione (S= espone una riga descrittiva con quantità, prezzo ivato ed eventuale moltiplicatore quantità)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_saqtaprzdescr { get; set; } = null!;

    /// <summary>
    /// IEEsponiTipoPagamento (S=espone sullo scontrino la lista dei &quot;Tipi pagamento&quot;, e relativi importi, indicati nella finestra &quot;Totali&quot; N=fisso Contanti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_saestppag { get; set; } = null!;

    /// <summary>
    /// IEMaxCaratteriDescrArt (numero di caratteri da esporre nel file SR_DATI.*, come descrizione dell&apos;articolo.Può assumere valori compresi tra 10 e 40)
    /// </summary>
    public short tb_samaxdesart { get; set; }

    /// <summary>
    /// IENomeFileSarema (Nome del file WPOS1 da generare)
    /// </summary>
    [StringLength(30)]
    public string? tb_sanomefile { get; set; }

    /// <summary>
    /// IENomeFileSemaforoSarema (Nome file semaforo WPOS1)
    /// </summary>
    [StringLength(30)]
    public string? tb_safilesema { get; set; }

    /// <summary>
    /// IEScontiAValore (S= sconti di riga/testata vengono esposti nello scontrino come sconto a valore e non in percentuale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sascval { get; set; } = null!;

    /// <summary>
    /// ComandoRegCassa (Stringa di comando che chiama programma per invio scontrino ad ECR)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_comando { get; set; }

    /// <summary>
    /// Comando Chiusura Cassa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_chiucas { get; set; }

    /// <summary>
    /// Comando apertura del cassetto del registratore di cassa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_apercass { get; set; }

    /// <summary>
    /// Comando per la lettura dati dal registratore di cassa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_lettura { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 1
    /// </summary>
    public int tb_cfgnum1 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 2
    /// </summary>
    public int tb_cfgnum2 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 3
    /// </summary>
    public int tb_cfgnum3 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 4
    /// </summary>
    public int tb_cfgnum4 { get; set; }

    /// <summary>
    /// Esponi valore netto nei resi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk1 { get; set; } = null!;

    /// <summary>
    /// Esponi informazioni sulla tessere e i punti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk2 { get; set; } = null!;

    /// <summary>
    /// Abilita note di credito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk3 { get; set; } = null!;

    /// <summary>
    /// Abilita tipo pagamento a credito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk4 { get; set; } = null!;

    /// <summary>
    /// Configurazione Display ECR
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr1 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Stringa 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr2 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Stringa 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr3 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Stringa 4
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr4 { get; set; }

    /// <summary>
    /// Il registratore supporta la stampa dei barcode
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_barcode { get; set; } = null!;

    /// <summary>
    /// Per eventuali configurazione Check 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk5 { get; set; } = null!;

    /// <summary>
    /// Per eventuali configurazione Check 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk6 { get; set; } = null!;

    /// <summary>
    /// Per eventuali configurazione Check 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk7 { get; set; } = null!;

    /// <summary>
    /// Per eventuali configurazione Check 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk8 { get; set; } = null!;

    /// <summary>
    /// Invia matricola su nota di accredito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_matricncdr { get; set; } = null!;

    /// <summary>
    /// Gestisce la lotteria degli scontrini
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_lotteria { get; set; } = null!;

    /// <summary>
    /// Matricola registratore di cassa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_matricola { get; set; }

    /// <summary>
    /// Invia il comando di cancellazione corrispettivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_comandodeld { get; set; } = null!;

    /// <summary>
    /// Integrazione con BLUETUBE
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_intbtube { get; set; } = null!;

    /// <summary>
    /// Nome file BLUETUBE
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string tb_filebtube { get; set; } = null!;
}
