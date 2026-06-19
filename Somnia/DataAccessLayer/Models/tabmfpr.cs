using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco liste movimenti finanz. previsti
/// </summary>
[PrimaryKey("tb_codmfpr", "codditt")]
[Table("tabmfpr")]
public partial class tabmfpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. id. lista di prod
    /// </summary>
    [Key]
    public short tb_codmfpr { get; set; }

    /// <summary>
    /// descrizone della lista
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desmfpr { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_mfprnote { get; set; }

    /// <summary>
    /// data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtcompmfpr { get; set; }
}
