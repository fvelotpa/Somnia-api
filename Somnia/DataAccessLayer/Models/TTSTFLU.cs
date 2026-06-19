using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_darave", "tt_origine", "tt_suborigine", "tt_tippaga", "tt_conto", "tt_progr", "codditt")]
[Table("TTSTFLUS")]
public partial class TTSTFLU
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// dare/avere (dare=entrata)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_darave { get; set; } = null!;

    /// <summary>
    /// Origine del record
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_origine { get; set; } = null!;

    /// <summary>
    /// Sotto origine
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_suborigine { get; set; } = null!;

    /// <summary>
    /// Tipo pagamento
    /// </summary>
    [Key]
    public short tt_tippaga { get; set; }

    /// <summary>
    /// Conto (banca, ecc.)
    /// </summary>
    [Key]
    public int tt_conto { get; set; }

    /// <summary>
    /// num. progressivo
    /// </summary>
    [Key]
    public int tt_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_descr { get; set; }

    /// <summary>
    /// cod. conto di controp.
    /// </summary>
    public int tt_controp { get; set; }

    /// <summary>
    /// Probabilità (Certo/probabile)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_probab { get; set; } = null!;

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_1 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_2 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_3 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_4 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_5 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_6 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_7 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_8 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_9 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_10 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_11 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_12 { get; set; }
}
