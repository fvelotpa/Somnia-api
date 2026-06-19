using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Coeff.di rivalutaz.immobili
/// </summary>
[PrimaryKey("tb_codrivi", "tb_anno")]
[Table("tabrivi")]
public partial class tabrivi
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codrivi { get; set; }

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
    public string? tb_desrivi { get; set; }

    /// <summary>
    /// Scaglione valore catastale per deduz.Ici terreni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_scagl { get; set; }

    /// <summary>
    /// % assogg.ICI / % di rivalutazione reddito
    /// </summary>
    public short tb_rivac { get; set; }
}
