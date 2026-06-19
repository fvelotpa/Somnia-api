using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Fatture (e note accr.) professionisti per cronologico e reg.  inc.pag.
/// </summary>
[PrimaryKey("codditt", "rx_datreg", "rx_numreg", "rx_rigareg")]
[Table("prfatt")]
public partial class prfatt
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
    public DateTime rx_datreg { get; set; }

    /// <summary>
    /// num. reg. contab.
    /// </summary>
    [Key]
    public int rx_numreg { get; set; }

    /// <summary>
    /// riga registrazione contabile (pn_riga)
    /// </summary>
    [Key]
    public int rx_rigareg { get; set; }

    /// <summary>
    /// Cod. conto cli/forn
    /// </summary>
    public int rx_conto { get; set; }

    /// <summary>
    /// tipo record: 1=fatt. a cliente  2=n.a. cliente 3=fattura da fornit. 4=n.a. da fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rx_tipork { get; set; } = null!;

    /// <summary>
    /// Alfa doc
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rx_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. doc
    /// </summary>
    public int rx_numdoc { get; set; }

    /// <summary>
    /// data doc.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rx_datdoc { get; set; }

    /// <summary>
    /// Cod. tipo assogg. rit.ac. (?)
    /// </summary>
    public short rx_codrtac { get; set; }

    /// <summary>
    /// tot. documento (al lordo della ritenuta)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_totdoc { get; set; }

    /// <summary>
    /// Importo netto (da incassare/pagare)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_netto { get; set; }

    /// <summary>
    /// Importo compenso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_compens { get; set; }

    /// <summary>
    /// Importo non soggetto a ritenuta (spese anticipate per conto di terzi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_nonsogg { get; set; }

    /// <summary>
    /// Iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_iva { get; set; }

    /// <summary>
    /// Importo rit. fiscale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_ritenut { get; set; }

    /// <summary>
    /// perc. ritenuta fiscale (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rx_perrite { get; set; }

    /// <summary>
    /// perc. compenso per ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rx_percomp { get; set; }

    /// <summary>
    /// flag. stampato su registri iva (caso del registro integrato di incassi/pagamenti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rx_flsta { get; set; } = null!;

    /// <summary>
    /// anno di competenza contabile/iva (1900-2100)
    /// </summary>
    public short rx_7annoc { get; set; }

    /// <summary>
    /// fattura chiusa/saldata (?)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rx_flchiu { get; set; } = null!;

    /// <summary>
    /// Importo netto incassato totale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rx_nettoinc { get; set; }
}
