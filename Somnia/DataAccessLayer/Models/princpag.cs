using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Incassi e pagamenti  professionisti per cronologico e reg.  inc.pag.
/// </summary>
[PrimaryKey("codditt", "rxp_datreg", "rxp_numreg", "rxp_rigareg")]
[Table("princpag")]
public partial class princpag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// data reg. contab.
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime rxp_datreg { get; set; }

    /// <summary>
    /// num. reg. contab.
    /// </summary>
    [Key]
    public int rxp_numreg { get; set; }

    /// <summary>
    /// riga registrazione contabile (pn_riga)
    /// </summary>
    [Key]
    public int rxp_rigareg { get; set; }

    /// <summary>
    /// data incasso/pagamento (null=non incassata)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rxp_dtincp { get; set; }

    /// <summary>
    /// data reg. contab. della fattura orig.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rxp_datregr { get; set; }

    /// <summary>
    /// num. reg. contab. della fattura orig.
    /// </summary>
    public int rxp_numregr { get; set; }

    /// <summary>
    /// riga registrazione contabile  della fatt. origin.
    /// </summary>
    public int rxp_rigaregr { get; set; }

    /// <summary>
    /// Cod. conto cli/forn
    /// </summary>
    public int rxp_conto { get; set; }

    /// <summary>
    /// tipo record: 1=incasso  2=n.a. cliente a storno fatt. 3=pagamento 4=n.a. da fornitore a storno fattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rxp_tipork { get; set; } = null!;

    /// <summary>
    /// Alfa doc
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rxp_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. doc
    /// </summary>
    public int rxp_numdoc { get; set; }

    /// <summary>
    /// data doc.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rxp_datdoc { get; set; }

    /// <summary>
    /// tot. incassato/pagato (pro-rata del netto)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_totincpag { get; set; }

    /// <summary>
    /// Importo documento (pro-rata)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_impdoc { get; set; }

    /// <summary>
    /// Importo compenso (pro-rata)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_compens { get; set; }

    /// <summary>
    /// Importo non soggetto a ritenuta (spese anticipate per conto di terzi) (pro-rata)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_nonsogg { get; set; }

    /// <summary>
    /// Iva (pro-rata)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_iva { get; set; }

    /// <summary>
    /// Importo rit. fiscale (pro-rata)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ritenut { get; set; }

    /// <summary>
    /// perc. ritenuta fiscale (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rxp_perrite { get; set; }

    /// <summary>
    /// perc. compenso per ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rxp_percomp { get; set; }

    /// <summary>
    /// anno di competenza contabile/iva (1900-2100)
    /// </summary>
    public short rxp_7annoc { get; set; }

    /// <summary>
    /// n. progressivo sul registro
    /// </summary>
    public int rxp_progrreg { get; set; }

    /// <summary>
    /// conto cassa/banca
    /// </summary>
    public int rxp_concasban { get; set; }

    /// <summary>
    /// Descr. conto cassa/banca (per il registro  cron.)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rxp_desconcb { get; set; }

    /// <summary>
    /// Importo da stampare nella colonna c/terzi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_impcterzi { get; set; }

    /// <summary>
    /// Importo da stampare nella colonna cassa/banca
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_impcasban { get; set; }
}
