using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Specie titoli
/// </summary>
[PrimaryKey("tb_codspti", "tb_anno")]
[Table("tabspti")]
public partial class tabspti
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codspti { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desspti { get; set; }

    /// <summary>
    /// Codice per modelli RAD
    /// </summary>
    public short tb_codrad { get; set; }

    /// <summary>
    /// Codice per modello 770/SK
    /// </summary>
    public short tb_cod770 { get; set; }
}
