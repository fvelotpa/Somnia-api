using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "sta_codcena", "sta_codcfam", "sta_commeca", "codditt")]
[Table("TTSTARSET")]
public partial class TTSTARSET
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// 0
    /// </summary>
    [Key]
    public short sta_codcena { get; set; }

    /// <summary>
    /// 0
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string sta_codcfam { get; set; } = null!;

    /// <summary>
    /// (es 101010000 per seterrpte, se aree 101000000, ecc.)
    /// </summary>
    [Key]
    public int sta_commeca { get; set; }

    /// <summary>
    /// margine prev.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sta_importop { get; set; }

    /// <summary>
    /// margine cons.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sta_importoc { get; set; }

    /// <summary>
    /// costi prev.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sta_costip { get; set; }

    /// <summary>
    /// costi consunt.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sta_costic { get; set; }

    /// <summary>
    /// ricavi prev
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sta_ricavip { get; set; }

    /// <summary>
    /// ricavi consunt.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sta_ricavic { get; set; }
}
