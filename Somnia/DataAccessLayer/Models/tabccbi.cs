using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("tabccbi")]
public partial class tabccbi
{
    /// <summary>
    /// Codice causale CBI
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codccbi { get; set; } = null!;

    /// <summary>
    /// Descrizione causale CBI
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desccbi { get; set; } = null!;

    /// <summary>
    /// Codice causale contabile
    /// </summary>
    public short tb_codcauc { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int tb_conto { get; set; }

    /// <summary>
    /// Codice contropartita
    /// </summary>
    public short tb_codcovg { get; set; }

    /// <summary>
    /// Segno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tb_segno { get; set; }
}
