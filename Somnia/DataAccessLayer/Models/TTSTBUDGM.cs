using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "stm_codcena", "stm_codcfam", "stm_commeca", "stm_subcommeca", "stm_mastro", "stm_conto", "stm_codart", "stm_codlavo", "stm_progr")]
[Table("TTSTBUDGM")]
public partial class TTSTBUDGM
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short stm_codcena { get; set; }

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string stm_codcfam { get; set; } = null!;

    [Key]
    public int stm_commeca { get; set; }

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string stm_subcommeca { get; set; } = null!;

    [Key]
    public int stm_mastro { get; set; }

    [Key]
    public int stm_conto { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string stm_codart { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? stm_desart { get; set; }

    [Key]
    public short stm_codlavo { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? stm_deslavo { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal stm_progr { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? stm_unmis { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal stm_quantp { get; set; }

    [Column(TypeName = "money")]
    public decimal stm_importop { get; set; }

    [Column(TypeName = "money")]
    public decimal stm_impolistp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal stm_quantc { get; set; }

    [Column(TypeName = "money")]
    public decimal stm_importoc { get; set; }

    [Column(TypeName = "money")]
    public decimal stm_impolistc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string stm_origine { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string stm_darave { get; set; } = null!;

    public int stm_controp { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? stm_datdoc { get; set; }

    public int stm_numdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string stm_alfdoc { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? stm_datreg { get; set; }

    public int stm_numreg { get; set; }

    public short stm_codcope { get; set; }

    /// <summary>
    /// Conto cont. gen.
    /// </summary>
    public int stm_contocg { get; set; }

    /// <summary>
    /// Liv. di ribaltamento (0=no rib 1=da centro com, 2 da centro aus., 3 da centro princ. a linee 4 a linee/art 5 a commessse 6 a linee/commesse  8=ratei/risc 9=libero storno)
    /// </summary>
    public short stm_livrib { get; set; }

    /// <summary>
    /// Cod. centro origine (da ribaltamento)
    /// </summary>
    public short stm_codcenaorig { get; set; }

    /// <summary>
    /// Cod. conto origine (da ribaltamento)
    /// </summary>
    public int stm_contoorig { get; set; }

    /// <summary>
    /// Tipo ore manod. (N=Normali, S=Straord, F=Fest, O=Notturni, G=nott./Festivi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string stm_tipore { get; set; } = null!;

    /// <summary>
    /// reg. integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string stm_integr { get; set; } = null!;

    /// <summary>
    /// Note riga commessa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? stm_note { get; set; }

    /// <summary>
    /// costo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal stm_costoun { get; set; }

    /// <summary>
    /// prezzo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal stm_przun { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int stm_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string stm_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal stm_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal stm_pmvaldis { get; set; }

    /// <summary>
    /// chiave di priana
    /// </summary>
    public int stm_paprogr { get; set; }

    /// <summary>
    /// chiave di movmag
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stm_mmtipork { get; set; }

    public short stm_mmanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? stm_mmserie { get; set; }

    public int stm_mmnumdoc { get; set; }

    public int stm_mmriga { get; set; }
}
