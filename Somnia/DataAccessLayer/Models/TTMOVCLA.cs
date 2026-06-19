using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("TTMOVCLA")]
public partial class TTMOVCLA
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    /// <summary>
    /// Tipo documento carico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_intipo { get; set; } = null!;

    /// <summary>
    /// Anno documento carico
    /// </summary>
    public short mc_inanno { get; set; }

    /// <summary>
    /// Serie documento carico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_inserie { get; set; } = null!;

    /// <summary>
    /// Numero documento carico
    /// </summary>
    public int mc_innum { get; set; }

    /// <summary>
    /// Riga documento carico
    /// </summary>
    public int mc_inriga { get; set; }

    /// <summary>
    /// Riga documento scarico
    /// </summary>
    public int mc_ouriga { get; set; }

    /// <summary>
    /// 1= carico, -1 =scarico
    /// </summary>
    public short mc_carscar { get; set; }

    /// <summary>
    /// Cod. articolo caricato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_incodart { get; set; } = null!;

    /// <summary>
    /// Quant. caricate
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_inquant { get; set; }

    /// <summary>
    /// Colli caricati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_incolli { get; set; }

    /// <summary>
    /// Cod. articolo scaricato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_oucodart { get; set; } = null!;

    /// <summary>
    /// Quant. scaricate
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_ouquant { get; set; }

    /// <summary>
    /// Colli scaricati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_oucolli { get; set; }

    /// <summary>
    /// Coeffic. di consumo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_coefcons { get; set; }

    /// <summary>
    /// Note da mm_note U
    /// </summary>
    [Unicode(false)]
    public string? mc_note { get; set; }

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short mc_infase { get; set; }

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short mc_oufase { get; set; }
}
