using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_progr", "codditt")]
[Table("TTNAVDOC")]
public partial class TTNAVDOC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_progr { get; set; }

    /// <summary>
    /// T=testata, R=riga
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipo { get; set; } = null!;

    /// <summary>
    /// nome tabella (TESTMAG, MOVMAG; ecc)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string tt_nometab { get; set; } = null!;

    /// <summary>
    /// tipo rk (A,B, O, ecc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    /// <summary>
    /// anno doc.
    /// </summary>
    public short tt_anno { get; set; }

    /// <summary>
    /// serie, se applicabile
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_serie { get; set; } = null!;

    /// <summary>
    /// num. doc o num ordine
    /// </summary>
    public int tt_numdoc { get; set; }

    /// <summary>
    /// numero riga se applicabile
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_riga { get; set; }

    /// <summary>
    /// riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_riferim { get; set; }

    /// <summary>
    /// anno partita
    /// </summary>
    public short tt_annpar { get; set; }

    /// <summary>
    /// serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_alfpar { get; set; } = null!;

    /// <summary>
    /// numero partita
    /// </summary>
    public int tt_numpar { get; set; }

    /// <summary>
    /// data partita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tt_datpar { get; set; }

    /// <summary>
    /// data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tt_datdoc { get; set; }

    /// <summary>
    /// cod. cli/forn
    /// </summary>
    public int tt_conto { get; set; }

    /// <summary>
    /// rag sociale conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_descr1 { get; set; }

    /// <summary>
    /// Num commessa
    /// </summary>
    public int tt_commeca { get; set; }

    /// <summary>
    /// descr. commessa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_descommeca { get; set; }

    /// <summary>
    /// cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_codart { get; set; }

    /// <summary>
    /// descr articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desart { get; set; }

    /// <summary>
    /// des interna su riga doc
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tt_desint { get; set; }

    /// <summary>
    /// note riga
    /// </summary>
    [Unicode(false)]
    public string? tt_note { get; set; }

    /// <summary>
    /// un. mis. principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tt_ump { get; set; }

    /// <summary>
    /// qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    /// <summary>
    /// prezzo (netto) se riga e se applicabile
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_prz { get; set; }

    /// <summary>
    /// valore riga (o val documento)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valore { get; set; }
}
