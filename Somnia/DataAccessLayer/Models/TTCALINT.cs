using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_conto", "tt_tiposaldo", "tt_dtvaluta", "tt_tasso", "codditt")]
[Table("TTCALINT")]
public partial class TTCALINT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice banca
    /// </summary>
    [Key]
    public int tt_conto { get; set; }

    /// <summary>
    /// Tipo blank=normale
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tiposaldo { get; set; } = null!;

    /// <summary>
    /// Data valuta
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tt_dtvaluta { get; set; }

    /// <summary>
    /// tasso
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tasso { get; set; }

    /// <summary>
    /// Numeri
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_numeri { get; set; }

    /// <summary>
    /// interessi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_inter { get; set; }
}
