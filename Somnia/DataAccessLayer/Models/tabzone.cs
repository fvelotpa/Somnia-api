using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Zone geografiche
/// </summary>
[PrimaryKey("tb_codzone", "codditt")]
[Table("tabzone")]
public partial class tabzone
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. zona
    /// </summary>
    [Key]
    public short tb_codzone { get; set; }

    /// <summary>
    /// Descrizione Zona
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_deszone { get; set; }
}
