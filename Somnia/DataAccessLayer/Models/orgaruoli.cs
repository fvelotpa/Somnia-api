using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Organigramma organizzativo (risorse e contatti)
/// </summary>
[PrimaryKey("og_progr", "og_codruaz", "codditt")]
[Table("orgaruoli")]
[Index("og_progr", Name = "orgaruoli_keysec")]
public partial class orgaruoli
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione
    /// </summary>
    [Key]
    public int og_progr { get; set; }

    /// <summary>
    /// Cod. ruolo aziendale
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string og_codruaz { get; set; } = null!;
}
