using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "pnc_progr", "pnc_rata", "pnc_datreg", "pnc_numreg", "pnc_riga", "pnc_datini")]
[Table("princomp")]
[Index("codditt", Name = "princomp_codditt")]
[Index("pnc_datreg", "pnc_numreg", "pnc_riga", "codditt", Name = "princomp_keyter")]
[Index("pnc_datini", Name = "princomp_pn_datini")]
public partial class princomp
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime pnc_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    [Key]
    public int pnc_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int pnc_riga { get; set; }

    /// <summary>
    /// Dalla Data competenza econom.
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime pnc_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pnc_datfin { get; set; }

    /// <summary>
    /// Importo (in negativo i mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pnc_importo { get; set; }

    /// <summary>
    /// Importo Dare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pnc_dare { get; set; }

    /// <summary>
    /// Importo Avere
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pnc_avere { get; set; }

    /// <summary>
    /// Progressivo testata (collegamento con pnratris)
    /// </summary>
    [Key]
    public int pnc_progr { get; set; }

    /// <summary>
    /// Rata (progressivo di riga a parità di testata)
    /// </summary>
    [Key]
    public int pnc_rata { get; set; }

    /// <summary>
    /// Giorni compresi tra data inizio e data fine
    /// </summary>
    public int pnc_giorni { get; set; }

    /// <summary>
    /// Data registrazione rateo/risc in CG in definitivo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnc_datregcg { get; set; }

    /// <summary>
    /// Numero registrazione rateo/risc in CG in definitivo
    /// </summary>
    public int pnc_numregcg { get; set; }

    /// <summary>
    /// Data storno registrazione rateo/risc in CG in definitivo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnc_datregcgs { get; set; }

    /// <summary>
    /// Numero storno registrazione rateo/risc in CG in definitivo
    /// </summary>
    public int pnc_numregcgs { get; set; }
}
