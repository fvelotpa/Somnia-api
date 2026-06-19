using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codtili")]
[Table("tabtili")]
public partial class tabtili
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice tipo lista
    /// </summary>
    [Key]
    public short tb_codtili { get; set; }

    /// <summary>
    /// descriizone tipo lista
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_destili { get; set; } = null!;
}
