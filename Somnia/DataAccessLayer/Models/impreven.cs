using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testata progetto
/// </summary>
[PrimaryKey("codditt", "ipr_anno", "ipr_serie", "ipr_idproj", "ipr_vers")]
[Table("impreven")]
public partial class impreven
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ipr_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ipr_serie { get; set; } = null!;

    /// <summary>
    /// ID progetto
    /// </summary>
    [Key]
    public int ipr_idproj { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public int ipr_vers { get; set; }

    /// <summary>
    /// Data apertura del progetto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ipr_datdoc { get; set; }

    /// <summary>
    /// Status preventivo (N=bozza; E=emesso; S=aperta commessa/accettato; R=rifiutato; C=chiuso, fatturato tutto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ipr_status { get; set; } = null!;

    /// <summary>
    /// N. commessa associata
    /// </summary>
    public int ipr_commeca { get; set; }

    /// <summary>
    /// Cod. articolo impianto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ipr_codartimp { get; set; }

    /// <summary>
    /// ID impianto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ipr_idimp { get; set; }

    /// <summary>
    /// Codice cliente
    /// </summary>
    public int ipr_conto { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int ipr_codlead { get; set; }

    /// <summary>
    /// Descrizione progetto (1)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ipr_descr1 { get; set; }

    /// <summary>
    /// Descrizione progetto (2)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ipr_descr2 { get; set; }

    /// <summary>
    /// Data apertura del progetto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ipr_dtaper { get; set; }

    /// <summary>
    /// Data conferma del progetto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ipr_dtconf { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ipr_note { get; set; }

    /// <summary>
    /// Listino per prezzi materiali
    /// </summary>
    public int ipr_listmat { get; set; }

    /// <summary>
    /// Listino per prezzi manodopera
    /// </summary>
    public int ipr_listman { get; set; }

    /// <summary>
    /// Listino per costi materiali
    /// </summary>
    public int ipr_listmatc { get; set; }

    /// <summary>
    /// Listino per costi manodopera
    /// </summary>
    public int ipr_listmanc { get; set; }

    /// <summary>
    /// Percentuale classe di ricarico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_percavlav1 { get; set; }

    /// <summary>
    /// Percentuale classe di ricarico 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_percavlav2 { get; set; }

    /// <summary>
    /// Percentuale classe di ricarico 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_percavlav3 { get; set; }

    /// <summary>
    /// Percentuale classe di ricarico 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_percavlav4 { get; set; }

    /// <summary>
    /// Percentuale classe di ricarico 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_percavlav5 { get; set; }

    /// <summary>
    /// Tipo preventivo (C=a corpo, E=in economia M=misto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ipr_tipopr { get; set; } = null!;

    /// <summary>
    /// Riferimento del richiedente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ipr_riferim { get; set; }

    /// <summary>
    /// Descr. estesa consegna (es. per conferma entro il...)
    /// </summary>
    [Unicode(false)]
    public string? ipr_desconsx { get; set; }

    /// <summary>
    /// Alla cortese att. di
    /// </summary>
    [Unicode(false)]
    public string? ipr_ca { get; set; }

    /// <summary>
    /// Modalità installazione
    /// </summary>
    [Unicode(false)]
    public string? ipr_modinst { get; set; }

    /// <summary>
    /// Modalità fatturazione
    /// </summary>
    [Unicode(false)]
    public string? ipr_modfatt { get; set; }

    /// <summary>
    /// Modalità pagamento
    /// </summary>
    [Unicode(false)]
    public string? ipr_despagax { get; set; }

    /// <summary>
    /// Giorni di validità dell&apos;offerta
    /// </summary>
    public int ipr_validgg { get; set; }

    /// <summary>
    /// Valore totale lordo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totlordo { get; set; }

    /// <summary>
    /// % sconto sul totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_scont1t { get; set; }

    /// <summary>
    /// Valore netto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totnetto { get; set; }

    /// <summary>
    /// % iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_perciva { get; set; }

    /// <summary>
    /// Valore totale iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_ivat { get; set; }

    /// <summary>
    /// Valore totale abbuono
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_scontot { get; set; }

    /// <summary>
    /// Totale documento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totdoc { get; set; }

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int ipr_contfatt { get; set; }

    /// <summary>
    /// Totale costi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totcos { get; set; }

    /// <summary>
    /// Totale costi consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totcoscons { get; set; }

    /// <summary>
    /// Totale fatturato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totfatt { get; set; }

    /// <summary>
    /// Totale programmato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totprogr { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ipr_opnomeinc { get; set; } = null!;

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ipr_ultagg { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ipr_opnome { get; set; } = null!;

    /// <summary>
    /// Descrizione progetto (1)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ipr_pathfile { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public int ipr_codese { get; set; }

    /// <summary>
    /// Codice cliente di destinazione
    /// </summary>
    public int ipr_contodest { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int ipr_coddest { get; set; }

    /// <summary>
    /// Codice 1.o Magaz.
    /// </summary>
    public short ipr_magaz { get; set; }

    /// <summary>
    /// Tipo reperimento costo (&apos;L&apos;=Listino, &apos;U&apos;=Ultimo costo, &apos;O&apos;=Ult. costo con oneri acc., &apos;M&apos;=Costo medio)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ipr_tipocosto { get; set; } = null!;

    /// <summary>
    /// Identificativo univoco del livello
    /// </summary>
    public int ipr_ivlid { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ipr_valuta { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_cambio { get; set; }

    /// <summary>
    /// Scorporo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ipr_scorpo { get; set; } = null!;

    /// <summary>
    /// Codice Lead Destinazione
    /// </summary>
    public int ipr_codleaddest { get; set; }

    /// <summary>
    /// Prezzo imposto manodopera
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_przmanod { get; set; }

    /// <summary>
    /// Utile d&apos;impresa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_utile { get; set; }

    /// <summary>
    /// Trattativa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_trattativa { get; set; }

    /// <summary>
    /// Totale documento con spese generali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totdocsp { get; set; }

    /// <summary>
    /// Totale documento generale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ipr_totdocge { get; set; }
}
