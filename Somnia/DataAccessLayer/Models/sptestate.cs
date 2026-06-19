using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "spt_idelab")]
[Table("sptestate")]
public partial class sptestate
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// N° elaborazione
    /// </summary>
    [Key]
    public int spt_idelab { get; set; }

    /// <summary>
    /// Data creazione elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spt_dataelab { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? spt_descriz { get; set; }

    /// <summary>
    /// Anno di riferimento
    /// </summary>
    public short spt_anno { get; set; }

    /// <summary>
    /// Mese di riferimento (quando richiesto)
    /// </summary>
    public short spt_mese { get; set; }

    /// <summary>
    /// Tipo di comunicazione (O=Ordinaria; S=Sostitutiva; A=Annullamento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_tipocom { get; set; } = null!;

    /// <summary>
    /// Protocollo di comunicazione da sostituire/annullare
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string spt_protcom { get; set; } = null!;

    /// <summary>
    /// Protocollo del documento da sostituire/annullare
    /// </summary>
    public int spt_protdoc { get; set; }

    /// <summary>
    /// Formato di comunicazione (A=Dati aggregati; B=Dati analitici)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_formato { get; set; } = null!;

    /// <summary>
    /// Operazioni documentate da fattura esposte in forma aggregata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroFA { get; set; } = null!;

    /// <summary>
    /// Operazioni senza fattura esposte in forma aggregata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroSA { get; set; } = null!;

    /// <summary>
    /// Operazioni con paesi Black List/operazioni con soggetti non residenti/acquisti servizi da non residenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroBL { get; set; } = null!;

    /// <summary>
    /// Fatture emesse/documenti riepilogativi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroFE { get; set; } = null!;

    /// <summary>
    /// Fatture ricevute/documenti riepilogativi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroFR { get; set; } = null!;

    /// <summary>
    /// Note di variazione emesse
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroNE { get; set; } = null!;

    /// <summary>
    /// Note di variazione ricevute
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroNR { get; set; } = null!;

    /// <summary>
    /// Operazioni senza fattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroDF { get; set; } = null!;

    /// <summary>
    /// Operazioni con soggetti non residenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroFN { get; set; } = null!;

    /// <summary>
    /// Operazioni legate al turismo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroSE { get; set; } = null!;

    /// <summary>
    /// Acquisti di servizi da non residenti/acquisti da operatori di San Marino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_quadroTU { get; set; } = null!;

    /// <summary>
    /// Usa arrotondamento per difetto (S\N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_arr { get; set; } = null!;

    /// <summary>
    /// Opzione di estrazione (A=Tipo Iva; E=Elenchi Iva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? spt_opzestr { get; set; }

    /// <summary>
    /// Partita IVA
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? spt_pariva { get; set; }

    /// <summary>
    /// Codice Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? spt_codfis { get; set; }

    /// <summary>
    /// Codice attività prevalente
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? spt_attivita { get; set; }

    /// <summary>
    /// Indirizzo mail
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_email { get; set; }

    /// <summary>
    /// Telefono
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_tel { get; set; }

    /// <summary>
    /// Fax
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_fax { get; set; }

    /// <summary>
    /// Cognome - dati anagrafici persona fisica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_cognome { get; set; }

    /// <summary>
    /// Nome - dati anagrafici persona fisica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_nome { get; set; }

    /// <summary>
    /// Sesso - dati anagrafici persona fisica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? spt_sesso { get; set; }

    /// <summary>
    /// Data di nascita - dati anagrafici persona fisica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? spt_datanasc { get; set; }

    /// <summary>
    /// Comune/stato estero di nascita - dati anagrafici persona fisica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_comune { get; set; }

    /// <summary>
    /// Provincia del comune di nascita - dati anagrafici persona fisica
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? spt_prov { get; set; }

    /// <summary>
    /// Ragione sociale - persona fisica non fisica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? spt_ragsoc { get; set; }

    /// <summary>
    /// Codice Fiscale del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? spt_codfisappr { get; set; }

    /// <summary>
    /// Codice carica del soggetto che effettua la comunicazione
    /// </summary>
    public int spt_codcarrappr { get; set; }

    /// <summary>
    /// Data inizio procedura o di decesso contribuente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? spt_datiniproc { get; set; }

    /// <summary>
    /// Data fine procedura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? spt_datfinproc { get; set; }

    /// <summary>
    /// Cognome del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_cognrappr { get; set; }

    /// <summary>
    /// Nome del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_nomerappr { get; set; }

    /// <summary>
    /// Data di nascita del soggetto che effettua la comunicazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? spt_datanascrappr { get; set; }

    /// <summary>
    /// Sesso del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? spt_sessorappr { get; set; }

    /// <summary>
    /// Comune o stato estero del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? spt_comurappr { get; set; }

    /// <summary>
    /// Provincia del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? spt_provrappr { get; set; }

    /// <summary>
    /// Ragione sociale del soggetto che effettua la comunicazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? spt_ragsocrappr { get; set; }

    /// <summary>
    /// Codice Fiscale del soggetto che assume l&apos;impegno alla trasmissione telematica
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? spt_codfisccaf { get; set; }

    /// <summary>
    /// Impegno a presentare in via telematica
    /// </summary>
    public int spt_impegno { get; set; }

    /// <summary>
    /// Numero iscrizione albo dei caf
    /// </summary>
    public int spt_numcaf { get; set; }

    /// <summary>
    /// Data impegno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? spt_datcaf { get; set; }
}
