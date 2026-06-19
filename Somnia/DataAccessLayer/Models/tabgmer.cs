using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi Merceologici
/// </summary>
[PrimaryKey("tb_codgmer", "codditt")]
[Table("tabgmer")]
public partial class tabgmer
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. gruppo merceologico
    /// </summary>
    [Key]
    public short tb_codgmer { get; set; }

    /// <summary>
    /// Descrizione Gruppo Merceologico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desgmer { get; set; }

    /// <summary>
    /// Nome file immagine
    /// </summary>
    [StringLength(50)]
    public string? tb_immagine { get; set; }
}
