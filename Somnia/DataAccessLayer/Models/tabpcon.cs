using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di piano dei conti
/// </summary>
[Table("tabpcon")]
public partial class tabpcon
{
    /// <summary>
    /// Codice PDC
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Descrizione PDC
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_despcon { get; set; }

    /// <summary>
    /// Struttura S=CCCMMSSSS o A=CCMMSSSSS B=MMMSSSSSS C=CCMSSSSSS D=CCCMSSSSS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_struttura { get; set; } = null!;

    /// <summary>
    /// Professionisti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_pcprof { get; set; } = null!;

    [InverseProperty("tb_codpconNavigation")]
    public virtual ICollection<tabgruc> tabgrucs { get; set; } = new List<tabgruc>();
}
