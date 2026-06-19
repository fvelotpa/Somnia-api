using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codcope", "tb_codcopec")]
[Table("tabcopc")]
public partial class tabcopc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Operaio
    /// </summary>
    [Key]
    public short tb_codcope { get; set; }

    /// <summary>
    /// Cod. Operaio collegato
    /// </summary>
    [Key]
    public short tb_codcopec { get; set; }
}
