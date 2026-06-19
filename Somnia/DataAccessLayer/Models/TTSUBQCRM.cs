using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "sc_conto", "sc_coddest", "sc_codlead", "sc_codleaddest")]
[Table("TTSUBQCRM")]
[Index("instid", Name = "TTSUBQCRM_keysec")]
public partial class TTSUBQCRM
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// conto (cod cliente)
    /// </summary>
    [Key]
    public int sc_conto { get; set; }

    /// <summary>
    /// destinazione (può essere zero o diverso da zero)
    /// </summary>
    [Key]
    public int sc_coddest { get; set; }

    /// <summary>
    /// cod. lead
    /// </summary>
    [Key]
    public int sc_codlead { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    [Key]
    public int sc_codleaddest { get; set; }
}
