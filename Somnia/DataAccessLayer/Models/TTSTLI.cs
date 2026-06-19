using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "sta_progr", "codditt")]
[Table("TTSTLI")]
public partial class TTSTLI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int sta_progr { get; set; }

    /// <summary>
    /// Cod. art.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sta_codart { get; set; } = null!;

    /// <summary>
    /// sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont1 { get; set; }

    /// <summary>
    /// sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont2 { get; set; }

    /// <summary>
    /// sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont3 { get; set; }

    /// <summary>
    /// sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont4 { get; set; }

    /// <summary>
    /// sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont5 { get; set; }

    /// <summary>
    /// sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont6 { get; set; }

    /// <summary>
    /// Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scdaquant { get; set; }

    /// <summary>
    /// A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scaquant { get; set; }

    /// <summary>
    /// Un.Mis (sconti)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_scunmis { get; set; } = null!;

    /// <summary>
    /// Prezzo 1
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz1 { get; set; }

    /// <summary>
    /// Cod. val. 1
    /// </summary>
    public short sta_codvalu1 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant1 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant1 { get; set; }

    /// <summary>
    /// Per qta rif. listino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_perqta1 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_unmis1 { get; set; } = null!;

    /// <summary>
    /// Prezzo 2
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz2 { get; set; }

    /// <summary>
    /// Cod. val. 2
    /// </summary>
    public short sta_codvalu2 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant2 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant2 { get; set; }

    /// <summary>
    /// Per qta rif. listino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_perqta2 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_unmis2 { get; set; } = null!;

    /// <summary>
    /// Prezzo 3
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz3 { get; set; }

    /// <summary>
    /// Cod. val. 3
    /// </summary>
    public short sta_codvalu3 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant3 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant3 { get; set; }

    /// <summary>
    /// Per qta rif. listino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_perqta3 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_unmis3 { get; set; } = null!;

    /// <summary>
    /// Prezzo 4
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz4 { get; set; }

    /// <summary>
    /// Cod. val. 4
    /// </summary>
    public short sta_codvalu4 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant4 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant4 { get; set; }

    /// <summary>
    /// Per qta rif. listino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_perqta4 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_unmis4 { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short sta_fase { get; set; }

    /// <summary>
    /// cod. lingua (per ora non usato ...)
    /// </summary>
    public short sta_codling { get; set; }

    /// <summary>
    /// Il primo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_prznet1 { get; set; } = null!;

    /// <summary>
    /// Il primo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_prznet2 { get; set; } = null!;

    /// <summary>
    /// Il primo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_prznet3 { get; set; } = null!;

    /// <summary>
    /// Il primo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_prznet4 { get; set; } = null!;

    /// <summary>
    /// secondo sconto1                                             &apos;Da qui nuovi 2011
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont1_2 { get; set; }

    /// <summary>
    /// secondo sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont2_2 { get; set; }

    /// <summary>
    /// secondo sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont3_2 { get; set; }

    /// <summary>
    /// secondo sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont4_2 { get; set; }

    /// <summary>
    /// secondo sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont5_2 { get; set; }

    /// <summary>
    /// secondo sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont6_2 { get; set; }

    /// <summary>
    /// secondo Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scdaquant_2 { get; set; }

    /// <summary>
    /// secondo A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scaquant_2 { get; set; }

    /// <summary>
    /// secondo Un.Mis (sconti)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_scunmis_2 { get; set; } = null!;

    /// <summary>
    /// Terzo sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont1_3 { get; set; }

    /// <summary>
    /// Terzo sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont2_3 { get; set; }

    /// <summary>
    /// Terzo sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont3_3 { get; set; }

    /// <summary>
    /// Terzo sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont4_3 { get; set; }

    /// <summary>
    /// Terzo sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont5_3 { get; set; }

    /// <summary>
    /// Terzo sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont6_3 { get; set; }

    /// <summary>
    /// Terzo Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scdaquant_3 { get; set; }

    /// <summary>
    /// Terzo A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scaquant_3 { get; set; }

    /// <summary>
    /// Terzo Un.Mis (sconti)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_scunmis_3 { get; set; } = null!;

    /// <summary>
    /// Quarto sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont1_4 { get; set; }

    /// <summary>
    /// Quarto sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont2_4 { get; set; }

    /// <summary>
    /// Quarto sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont3_4 { get; set; }

    /// <summary>
    /// Quarto sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont4_4 { get; set; }

    /// <summary>
    /// Quarto sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont5_4 { get; set; }

    /// <summary>
    /// Quarto sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont6_4 { get; set; }

    /// <summary>
    /// Quarto Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scdaquant_4 { get; set; }

    /// <summary>
    /// Quarto A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scaquant_4 { get; set; }

    /// <summary>
    /// Quarto Un.Mis (sconti)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_scunmis_4 { get; set; } = null!;

    /// <summary>
    /// Prezzo 5
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz5 { get; set; }

    /// <summary>
    /// Cod. val. 5
    /// </summary>
    public short sta_codvalu5 { get; set; }

    /// <summary>
    /// Da quantità 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant5 { get; set; }

    /// <summary>
    /// A quantità 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant5 { get; set; }

    /// <summary>
    /// Per qta rif. listino 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_perqta5 { get; set; }

    /// <summary>
    /// un. misura prezzo 5
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_unmis5 { get; set; } = null!;

    /// <summary>
    /// Il quinto prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_prznet5 { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    public int? sta_conto { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int sta_coddest { get; set; }
}
