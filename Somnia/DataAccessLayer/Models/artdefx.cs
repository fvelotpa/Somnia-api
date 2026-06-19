using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi consolidati Articoli
/// </summary>
[PrimaryKey("adx_codart", "adx_fase", "codditt")]
[Table("artdefx")]
public partial class artdefx
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string adx_codart { get; set; } = null!;

    /// <summary>
    /// Esistenza (tutti i mag)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adx_esist { get; set; }

    /// <summary>
    /// Valore esistenza  (tutti i mag)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal adx_valesi { get; set; }

    /// <summary>
    /// Giacenza iniziale (tutti i mag)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adx_giaini { get; set; }

    /// <summary>
    /// Valore Giacenza Iniziale (tutti i mag)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal adx_vgiaini { get; set; }

    /// <summary>
    /// Quantita&apos; carichi per calcolo costo medio dell&apos;anno (tutti i mag)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adx_qtalif { get; set; }

    /// <summary>
    /// Valore carichi per calcolo costo medio dell&apos;anno (tutti i mag)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal adx_vqtalif { get; set; }

    /// <summary>
    /// Ultimo costo d&apos;acquisto (tutti i mag)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal adx_ultcos { get; set; }

    /// <summary>
    /// ultimo costo d&apos;acquisto comprese spese acc. (tutti i mag)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal adx_peucos { get; set; }

    /// <summary>
    /// Ultimo prezzo di vendita (tutti i mag)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal adx_ultpre { get; set; }

    /// <summary>
    /// Data ultimo carico (tutti i mag)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime adx_dtulcar { get; set; }

    /// <summary>
    /// Data ultimo scarico (tutti i mag)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime adx_dtulsca { get; set; }

    /// <summary>
    /// Tipo valorizz. applicato in invent. finale
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string adx_tipval { get; set; } = null!;

    /// <summary>
    /// Esistenza (mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adx_lesist { get; set; }

    /// <summary>
    /// Valore esistenza da invent. finale(mag. merce propria)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal adx_lvalesi { get; set; }

    /// <summary>
    /// Giacenza iniziale(mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adx_lgiaini { get; set; }

    /// <summary>
    /// Valore Giacenza Iniziale(mag. merce propria)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal adx_lvgiaini { get; set; }

    /// <summary>
    /// Quantita&apos; carichi per calcolo costo medio dell&apos;anno(mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal adx_lqtalif { get; set; }

    /// <summary>
    /// Valore carichi per calcolo costo medio dell&apos;anno(mag. merce propria)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal adx_lvqtalif { get; set; }

    /// <summary>
    /// Ultimo costo d&apos;acquisto(mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal adx_lultcos { get; set; }

    /// <summary>
    /// ultimo costo d&apos;acquisto comprese spese acc.(mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal adx_lpeucos { get; set; }

    /// <summary>
    /// Prezzo un. attribuito in inv. finale(mag. merce propria)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal adx_lprezzo { get; set; }

    /// <summary>
    /// Data ultimo carico(mag. merce propria)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime adx_ldtulcar { get; set; }

    /// <summary>
    /// Data ultimo scarico(mag. merce propria)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime adx_ldtulsca { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short adx_fase { get; set; }

    [ForeignKey("adx_codart, codditt")]
    [InverseProperty("artdefxes")]
    public virtual artico artico { get; set; } = null!;
}
