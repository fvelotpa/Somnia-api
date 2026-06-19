using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codseat")]
[Table("tabseat")]
public partial class tabseat
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Set Attributi
    /// </summary>
    [Key]
    public short tb_codseat { get; set; }

    /// <summary>
    /// Descrizione Set Attributi
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desseat { get; set; }
}
