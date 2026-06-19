using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamento TABRECP e TABRETT
/// </summary>
[PrimaryKey("codditt", "rel_codrett", "rel_codrecp")]
[Table("relinkct")]
public partial class relinkct
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Tipo Tessera
    /// </summary>
    [Key]
    public int rel_codrett { get; set; }

    /// <summary>
    /// Codice catalogo Premi
    /// </summary>
    [Key]
    public int rel_codrecp { get; set; }
}
