using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codtgua")]
[Table("tabtgua")]
public partial class tabtgua
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice guasto
    /// </summary>
    [Key]
    public short tb_codtgua { get; set; }

    /// <summary>
    /// Descrizione guasto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_destgua { get; set; } = null!;
}
