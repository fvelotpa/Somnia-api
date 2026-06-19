using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "rl_codart", "rl_matric", "rl_codtchi")]
[Table("nnmatrdate")]
public partial class nnmatrdate
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod articolo del prodotto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rl_codart { get; set; } = null!;

    /// <summary>
    /// matricola
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string rl_matric { get; set; } = null!;

    /// <summary>
    /// Cod. tipo chiamata (-&gt;tabtchi)
    /// </summary>
    [Key]
    public short rl_codtchi { get; set; }

    /// <summary>
    /// data chiusura chiamata con successo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rl_dteseg { get; set; }

    /// <summary>
    /// cod. chiamata a cui si riferisce la data chiusura con successo
    /// </summary>
    public int rl_codchia { get; set; }
}
