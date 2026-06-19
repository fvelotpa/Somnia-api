using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "aa_codcent", "aa_codart", "codditt")]
[Table("TTASARTCE")]
public partial class TTASARTCE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. centro
    /// </summary>
    [Key]
    public short aa_codcent { get; set; }

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string aa_codart { get; set; } = null!;

    /// <summary>
    /// des articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? aa_descr { get; set; }

    /// <summary>
    /// qta tot da produrre di prodotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_qtatotdapr { get; set; }

    /// <summary>
    /// nturni (?)
    /// </summary>
    public short aa_nturni { get; set; }

    /// <summary>
    /// Qta fattibile in un giorno di prodotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_qtafattg { get; set; }

    /// <summary>
    /// qta da produrre nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g01 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g02 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g03 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g04 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g05 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g06 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g07 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g08 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g09 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g10 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g11 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g12 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g13 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g14 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g15 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g16 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g17 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g18 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g19 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g20 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g21 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g22 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g23 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g24 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g25 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal aa_g26 { get; set; }

    /// <summary>
    /// data cons. 1.o ordine di lav
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? aa_datcord { get; set; }

    /// <summary>
    /// Num. 1.o ordine di lav
    /// </summary>
    public int aa_numord { get; set; }

    /// <summary>
    /// Serie 1.o ordine di lav
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string aa_serord { get; set; } = null!;

    /// <summary>
    /// Anno 1.o ord. di lav.
    /// </summary>
    public short aa_annord { get; set; }
}
