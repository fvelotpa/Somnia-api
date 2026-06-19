using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_tipork", "tt_abi", "tt_cab", "tt_codbanc", "tt_tiposaldo", "tt_codvfgr", "tt_codvfde", "tt_origine")]
[Table("TTSTTFTE")]
public partial class TTSTTFTE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// 0 = banche (dati canalizzati), 1 = riepilogo non canalizzati
    /// </summary>
    [Key]
    public short tt_tipork { get; set; }

    /// <summary>
    /// Cod. Abi
    /// </summary>
    [Key]
    public int tt_abi { get; set; }

    /// <summary>
    /// Cod. Cab
    /// </summary>
    [Key]
    public int tt_cab { get; set; }

    /// <summary>
    /// Codice banca
    /// </summary>
    [Key]
    public short tt_codbanc { get; set; }

    /// <summary>
    /// &quot;A&quot; = banca saldo corrente, &quot;B&quot; = banca saldo corrente + dati meno certi, &quot;C&quot; = disponibile (&quot;B&quot; di tutti abi+cab+ fido), &quot;D&quot;, &quot;E&quot;,&quot;F&quot;, &quot;I&quot; = incassi no canalizzati, &quot;P&quot; = pagam. no canalizzati, &quot;V&quot; =  saldo generale previsto, &quot;Z&quot; = disponibilità prevista
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_tiposaldo { get; set; } = null!;

    /// <summary>
    /// importo periodo 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp1 { get; set; }

    /// <summary>
    /// importo periodo 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp2 { get; set; }

    /// <summary>
    /// importo periodo 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp3 { get; set; }

    /// <summary>
    /// importo periodo 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp4 { get; set; }

    /// <summary>
    /// importo periodo 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp5 { get; set; }

    /// <summary>
    /// importo periodo 6
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp6 { get; set; }

    /// <summary>
    /// importo periodo 7
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp7 { get; set; }

    /// <summary>
    /// importo periodo 8
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp8 { get; set; }

    /// <summary>
    /// importo periodo 9
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp9 { get; set; }

    /// <summary>
    /// importo periodo 10
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp10 { get; set; }

    /// <summary>
    /// importo periodo 11
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp11 { get; set; }

    /// <summary>
    /// importo periodo 12
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp12 { get; set; }

    /// <summary>
    /// Fido(copiato da tabbanc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_fido { get; set; }

    /// <summary>
    /// cash flow: codice gruppo voci finanziarie
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_codvfgr { get; set; } = null!;

    /// <summary>
    /// cash flow: dettaglio voce finanziaria
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tt_codvfde { get; set; } = null!;

    /// <summary>
    /// cash flow: origine (da scadenec) : &apos; &apos;=dato certo (scadne o prinot) X=manuale-previsionali, O=ordini   R=impegni   B = ddt em da fatt   M=ddt ric da fatt.   A=    D=   F= ***
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_origine { get; set; } = null!;
}
