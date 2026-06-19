using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi commesse
/// </summary>
[PrimaryKey("tb_codtcom", "codditt")]
[Table("tabtcom")]
public partial class tabtcom
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo commessa
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtcom { get; set; } = null!;

    /// <summary>
    /// descr. tipo commessa
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_destcom { get; set; } = null!;
}
