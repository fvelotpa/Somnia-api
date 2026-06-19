using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "str_codcena", "str_mastro", "str_conto", "str_contoorig", "str_brcodcena", "str_brcommeca", "str_brcodcfam", "str_brcodart", "codditt")]
[Table("TTSTRIBAL")]
public partial class TTSTRIBAL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// centro origine
    /// </summary>
    [Key]
    public short str_codcena { get; set; }

    [Key]
    public int str_mastro { get; set; }

    /// <summary>
    /// conto originario di costo
    /// </summary>
    [Key]
    public int str_conto { get; set; }

    /// <summary>
    /// conto orig del conto origine
    /// </summary>
    [Key]
    public int str_contoorig { get; set; }

    /// <summary>
    /// importo da budget
    /// </summary>
    [Column(TypeName = "money")]
    public decimal str_importop { get; set; }

    /// <summary>
    /// importo consuntivo da movimenti (priana+movmag)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal srt_importoc { get; set; }

    /// <summary>
    /// origine (da budget)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string str_origine { get; set; } = null!;

    /// <summary>
    /// avere /dare (da budget) A=ricavo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string str_darave { get; set; } = null!;

    /// <summary>
    /// centro destinaz
    /// </summary>
    [Key]
    public short str_brcodcena { get; set; }

    /// <summary>
    /// cod. commessa destinaz
    /// </summary>
    [Key]
    public int str_brcommeca { get; set; }

    /// <summary>
    /// famiglia/linea destinaz
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string str_brcodcfam { get; set; } = null!;

    /// <summary>
    /// cod. art. destinazione
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string str_brcodart { get; set; } = null!;

    /// <summary>
    /// base rip. importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal str_brimporto { get; set; }

    /// <summary>
    /// base rip. quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal str_brquant { get; set; }

    /// <summary>
    /// base rip. coefficente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal str_brcoeff { get; set; }

    /// <summary>
    /// importo attribuito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal str_paimportoda { get; set; }

    /// <summary>
    /// dare avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string str_padarave { get; set; } = null!;

    /// <summary>
    /// importo attribuito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal str_paimporto { get; set; }

    /// <summary>
    /// id. priana
    /// </summary>
    public int str_paprogr { get; set; }

    /// <summary>
    /// liv. di rivaltamento
    /// </summary>
    public short str_palivrib { get; set; }
}
