using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni articoli/ubicazioni
/// </summary>
[PrimaryKey("aub_codart", "aub_codgrlo", "aub_zona", "aub_scaff", "aub_posiz", "aub_piano", "aub_cella", "aub_magaz", "codditt")]
[Table("artubic")]
[Index("aub_codgrlo", Name = "artubic_KEYTER")]
[Index("aub_magaz", Name = "artubic_keysec")]
public partial class artubic
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// tipo rk : A= per articolo G=per gruppo logistico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aub_tipork { get; set; } = null!;

    /// <summary>
    /// cod. gruppo logistico
    /// </summary>
    [Key]
    public int aub_codgrlo { get; set; }

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string aub_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino (anche zero..)
    /// </summary>
    [Key]
    public short aub_magaz { get; set; }

    /// <summary>
    /// zona (&apos;#&apos; = tutti)
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string aub_zona { get; set; } = null!;

    /// <summary>
    /// scaffale-corsia (&apos;#&apos; = tutti)
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string aub_scaff { get; set; } = null!;

    /// <summary>
    /// Posizione (= montante) (&apos;#&apos; = tutti)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string aub_posiz { get; set; } = null!;

    /// <summary>
    /// Piano (&apos;#&apos; = tutti)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string aub_piano { get; set; } = null!;

    /// <summary>
    /// cella (&apos;#&apos; = tutti)
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string aub_cella { get; set; } = null!;

    /// <summary>
    /// scorta minima (per ora non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aub_scominpk { get; set; }
}
