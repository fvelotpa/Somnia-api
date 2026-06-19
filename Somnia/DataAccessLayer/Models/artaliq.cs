using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "art_codart", "art_codstat")]
[Table("artaliq")]
public partial class artaliq
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string art_codart { get; set; } = null!;

    /// <summary>
    /// Codice Stato
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string art_codstat { get; set; } = null!;

    /// <summary>
    /// Tipo aliquota OSS
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string art_tipoaliqoss { get; set; } = null!;
}
