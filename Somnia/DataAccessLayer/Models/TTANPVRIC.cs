using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "vr_codtric", "vr_codvric", "vr_codpcon", "vr_conto", "vr_codmast", "vr_tipsald", "codditt")]
[Table("TTANPVRIC")]
public partial class TTANPVRIC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice tipo riclassificazione
    /// </summary>
    [Key]
    public short vr_codtric { get; set; }

    /// <summary>
    /// Voce riclasificazione (riga)
    /// </summary>
    [Key]
    public int vr_codvric { get; set; }

    /// <summary>
    /// Cod. PDC
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string vr_codpcon { get; set; } = null!;

    /// <summary>
    /// Cod. sottoconto
    /// </summary>
    [Key]
    public int vr_conto { get; set; }

    /// <summary>
    /// Cod. mastro (alternativo al campo sopra)
    /// </summary>
    [Key]
    public int vr_codmast { get; set; }

    /// <summary>
    /// Tipo saldo E=entrambi D=dare A=avere
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string vr_tipsald { get; set; } = null!;

    /// <summary>
    /// Tipo valore : 0=saldo contabile deducibile (B),  6=quota ded. del saldo(D)  7 =quota inded. del saldo(E) 8=saldo contab indeduc (C) 9=saldo contabile civilistico (A) (da proporre in anpvric)
    /// </summary>
    public short vr_tipoval { get; set; }

    /// <summary>
    /// Tipo valore da prelevare da archivio cesp. : 0=investimenti, 1=ammortamenti, 2=cessioni, 3=inv. netti, 4=manut.e rip. 5=non interessa
    /// </summary>
    public short vr_tipovalces { get; set; }

    /// <summary>
    /// importo contabile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal vr_importo { get; set; }

    /// <summary>
    /// descrizione del conto o del mastro (decodificato da anagra o tabmast)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? vr_descr { get; set; }

    /// <summary>
    /// imp. deducibile (dal contabile)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal vr_impdedc { get; set; }
}
