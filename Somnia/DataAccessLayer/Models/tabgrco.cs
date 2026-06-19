using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codgrco")]
[Table("tabgrco")]
public partial class tabgrco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice gruppo costi
    /// </summary>
    [Key]
    public short tb_codgrco { get; set; }

    /// <summary>
    /// Descrizione gruppo costi
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desgrco { get; set; } = null!;
}
