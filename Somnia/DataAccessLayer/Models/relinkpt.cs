using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamento TABREPR e TABRETT
/// </summary>
[PrimaryKey("codditt", "rel_codrett", "rel_codrepr")]
[Table("relinkpt")]
public partial class relinkpt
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
    /// Codice promozione
    /// </summary>
    [Key]
    public int rel_codrepr { get; set; }

    /// <summary>
    /// Promozione abilitata nel tipo tessera
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rel_abilitato { get; set; } = null!;

    /// <summary>
    /// Priorità di applicazione promozione (priorità massima 1)
    /// </summary>
    public int rel_prior { get; set; }

    /// <summary>
    /// Se applicata questa promoz. le successive non verranno applicate
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rel_interrompi { get; set; } = null!;
}
