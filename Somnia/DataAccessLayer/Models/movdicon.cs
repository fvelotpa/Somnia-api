using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe condizioni  distinta base (CP3)
/// </summary>
[PrimaryKey("mdc_coddb", "mdc_riga", "mdc_progr", "codditt")]
[Table("movdicon")]
public partial class movdicon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdc_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_riga { get; set; }

    /// <summary>
    /// progressivo automatico singola condizione
    /// </summary>
    [Key]
    public int mdc_progr { get; set; }

    /// <summary>
    /// unità misura tecnica (non usato, per ora)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mdc_unmis { get; set; } = null!;

    /// <summary>
    /// quantità di impiegi in um tecnica
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_quant { get; set; }

    /// <summary>
    /// unità misura principale articolo figlio (non usato per ora)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mdc_ump { get; set; } = null!;

    /// <summary>
    /// quantità di impiego in ump
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_quantump { get; set; }

    /// <summary>
    /// Flag quantità variabile  (CP3) S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mdc_flqtavcp3 { get; set; } = null!;

    /// <summary>
    /// Flag di richiamo per la quantità calcolata  (CP3) S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mdc_flqtaccp3 { get; set; } = null!;

    /// <summary>
    /// moltiplicatore formula (CP3) -0,1, 0, 10, 100 ecc.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_moltform { get; set; }

    /// <summary>
    /// note fattore moltiplicativo (CP3)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mdc_notemolt { get; set; }

    [InverseProperty("movdicon")]
    public virtual ICollection<movdicoc> movdicocs { get; set; } = new List<movdicoc>();
}
