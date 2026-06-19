using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aree download (SS)
/// </summary>
[PrimaryKey("aff_progr", "codditt")]
[Table("ssareeftp")]
public partial class ssareeftp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// chiave : num pregrissivo id della&apos;area ftp
    /// </summary>
    [Key]
    public int aff_progr { get; set; }

    /// <summary>
    /// nome (descr dell0area ftp (può essere il nome delpartner)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string aff_nomearea { get; set; } = null!;

    /// <summary>
    /// percorso relativo della cartella
    /// </summary>
    [StringLength(255)]
    public string? aff_path { get; set; }

    /// <summary>
    /// cod. cliente (cod. del partne/ utf, 0=se non è un area specifica di un rive/utf)
    /// </summary>
    public int? aff_conto { get; set; }
}
