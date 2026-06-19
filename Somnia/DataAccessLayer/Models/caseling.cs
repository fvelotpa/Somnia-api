using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Caselle configuratore descr in lingua
/// </summary>
[PrimaryKey("cal_codconf", "cal_casid", "cal_codling", "codditt")]
[Table("caseling")]
public partial class caseling
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. articolo (neutro)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cal_codconf { get; set; } = null!;

    /// <summary>
    /// identif. casella
    /// </summary>
    [Key]
    public int cal_casid { get; set; }

    /// <summary>
    /// cod. lingua
    /// </summary>
    [Key]
    public short cal_codling { get; set; }

    /// <summary>
    /// Descr. casella (/insieme)
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string cal_descase { get; set; } = null!;

    /// <summary>
    /// Descr. ridotta casella (per compos. descriz. art. configurato)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string cal_desridot { get; set; } = null!;
}
