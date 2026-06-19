using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codabco")]
[Table("tababco")]
public partial class tababco
{
    /// <summary>
    /// Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Abbinamento Colori
    /// </summary>
    [Key]
    public short tb_codabco { get; set; }

    /// <summary>
    /// Descr. Abbinamento Colori
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string tb_desabco { get; set; } = null!;

    /// <summary>
    /// Cod. Variante Padre
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codvarp { get; set; } = null!;

    /// <summary>
    /// Cod. Variante Figlio
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codvarf { get; set; } = null!;
}
