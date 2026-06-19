using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_tiporiga", "tt_coddcvd", "tt_tpcashflow", "tt_coddcvg")]
[Table("TTSTDCDC")]
public partial class TTSTDCDC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// &quot;B&quot;=banca, &quot;D&quot;=dettaglio, &quot;G&quot;=gruppo, &quot;T&quot;=testata, &quot;I&quot;=indice, &quot;P&quot;=piede
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tt_tiporiga { get; set; } = null!;

    /// <summary>
    /// dettaglio DSCR
    /// </summary>
    [Key]
    public short tt_coddcvd { get; set; }

    /// <summary>
    /// &quot;N=numeratore, &quot;D&quot;=denominatore
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tpcashflow { get; set; } = null!;

    /// <summary>
    /// codice gruppo DSCR
    /// </summary>
    [Key]
    public short tt_coddcvg { get; set; }

    /// <summary>
    /// importo mese 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp1 { get; set; }

    /// <summary>
    /// importo mese 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp2 { get; set; }

    /// <summary>
    /// importo mese 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp3 { get; set; }

    /// <summary>
    /// importo mese 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp4 { get; set; }

    /// <summary>
    /// importo mese 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp5 { get; set; }

    /// <summary>
    /// importo mese 6
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp6 { get; set; }

    /// <summary>
    /// importo totale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impTot { get; set; }

    /// <summary>
    /// importo mese 7
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp7 { get; set; }

    /// <summary>
    /// importo mese 8
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp8 { get; set; }

    /// <summary>
    /// importo mese 9
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp9 { get; set; }

    /// <summary>
    /// importo mese 10
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp10 { get; set; }

    /// <summary>
    /// importo mese 11
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp11 { get; set; }

    /// <summary>
    /// importo mese 12
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp12 { get; set; }
}
