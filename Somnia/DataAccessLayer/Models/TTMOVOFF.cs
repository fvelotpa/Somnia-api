using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("mo_riga", "instid")]
[Table("TTMOVOFF")]
[Index("mo_codart", Name = "TTMOVOFF_key11")]
public partial class TTMOVOFF
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int mo_riga { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    /// <summary>
    /// Data Consegna (non obbl.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_datcons { get; set; }

    /// <summary>
    /// consegna : giorni dalla conferma
    /// </summary>
    public short mo_consggconf { get; set; }

    /// <summary>
    /// unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_unmis { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    /// <summary>
    /// Colli ordinati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colli { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant { get; set; }

    /// <summary>
    /// Evasione C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezzo { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont3 { get; set; }

    /// <summary>
    /// Cod. Iva
    /// </summary>
    public short mo_codiva { get; set; }

    /// <summary>
    /// Prezzo Iva compresa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_preziva { get; set; }

    /// <summary>
    /// prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezvalc { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mo_note { get; set; }

    /// <summary>
    /// Stampa/omaggi/sc merce
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_stasino { get; set; } = null!;

    /// <summary>
    /// Prezzo di listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prelist { get; set; }

    /// <summary>
    /// Cod. linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mo_codcfam { get; set; } = null!;

    /// <summary>
    /// Valore  della riga ordine (qta * prz / perqta - sconti )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    /// <summary>
    /// Descizione aggiuntiva
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desint { get; set; }

    /// <summary>
    /// Unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_ump { get; set; } = null!;

    /// <summary>
    /// Confermato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_confermato { get; set; } = null!;

    /// <summary>
    /// Rilasciato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_rilasciato { get; set; } = null!;

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perqta { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int mo_ktriga { get; set; }

    /// <summary>
    /// Prezzo con iva in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezivav { get; set; }

    /// <summary>
    /// Valore residuo riga in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valorev { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont6 { get; set; }

    /// <summary>
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprznet { get; set; } = null!;

    /// <summary>
    /// Flag riga a forfait (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flforf { get; set; } = null!;

    /// <summary>
    /// Un. Mis. prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_umprz { get; set; } = null!;

    /// <summary>
    /// fase : --- sotto aggiunti
    /// </summary>
    public short mo_fase { get; set; }

    /// <summary>
    /// cod. fornitore
    /// </summary>
    public int mo_codforn { get; set; }

    /// <summary>
    /// Prezzo di costo (acquisto)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_costo { get; set; }

    /// <summary>
    /// perc. ricarico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perrica { get; set; }

    /// <summary>
    /// percorso file da stampare (word)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mo_pathfile { get; set; }

    /// <summary>
    /// Cod. promozione
    /// </summary>
    public short mo_codtpro { get; set; }

    /// <summary>
    /// unbound
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desciva { get; set; }

    /// <summary>
    /// unbound
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_desforn { get; set; }

    /// <summary>
    /// unbound
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mo_destpro { get; set; }

    /// <summary>
    /// unbound
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_descfam { get; set; }

    /// <summary>
    /// abbandonato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_abband { get; set; } = null!;

    /// <summary>
    /// Data Conferma cliente (non obbl.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_datconf { get; set; }

    /// <summary>
    /// cod. causale rifiuto (non gestito per ora)
    /// </summary>
    public short mo_codmsos { get; set; }

    /// <summary>
    /// descr. (unbound) motivazione rifiuto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mo_desmsos { get; set; }

    /// <summary>
    /// collegam. alla riga di attprevc
    /// </summary>
    public int mo_codattp { get; set; }

    /// <summary>
    /// collegam. alla riga di nnricambi
    /// </summary>
    public int mo_codrica { get; set; }

    /// <summary>
    /// Riga di attprevcd
    /// </summary>
    public short mo_apriga { get; set; }
}
