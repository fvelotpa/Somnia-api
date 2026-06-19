using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "lcm_progr", "lcm_tipork", "lcm_riga", "lcm_rigaa")]
[Table("avlavpmat")]
public partial class avlavpmat
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// n. progressivo attribuito
    /// </summary>
    [Key]
    public int lcm_progr { get; set; }

    /// <summary>
    /// T = articolo prodotto, U = articolo consumato
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string lcm_tipork { get; set; } = null!;

    /// <summary>
    /// 0 = riga materiale prodotto, &gt; 0 riga materiali cosumati riferiti tutti allo stesso barcode
    /// </summary>
    [Key]
    public int lcm_riga { get; set; }

    /// <summary>
    /// sottoriga di riga principale per poter indicare più matricole
    /// </summary>
    [Key]
    public int lcm_rigaa { get; set; }

    /// <summary>
    /// cod. articolo prodotto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lcm_codart { get; set; } = null!;

    /// <summary>
    /// Descrizione Articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string lcm_descr { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    public short lcm_fase { get; set; }

    /// <summary>
    /// Descrizione fase Articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lcm_desfase { get; set; }

    /// <summary>
    /// colli consumati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_colli { get; set; }

    /// <summary>
    /// Quantità prodotta / consumata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_qta { get; set; }

    /// <summary>
    /// Lotto
    /// </summary>
    public int lcm_lotto { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? lcm_matric { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string lcm_ubicaz { get; set; } = null!;

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short lcm_magaz { get; set; }

    /// <summary>
    /// Tipo Documento ordine impegno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? lcm_ortipo { get; set; }

    /// <summary>
    /// Anno Ordine/impegno
    /// </summary>
    public short lcm_oranno { get; set; }

    /// <summary>
    /// Serie Ordine/impegno
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? lcm_orserie { get; set; }

    /// <summary>
    /// Numero Ordine/Impegno
    /// </summary>
    public int lcm_ornum { get; set; }

    /// <summary>
    /// Riga Ordine/impegno
    /// </summary>
    public int lcm_orriga { get; set; }
}
