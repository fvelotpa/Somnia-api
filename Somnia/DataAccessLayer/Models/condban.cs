using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Condizioni bancarie (tabella banche)
/// </summary>
[PrimaryKey("cb_codbanc", "cb_causale", "codditt")]
[Table("condban")]
public partial class condban
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice banca
    /// </summary>
    [Key]
    public short cb_codbanc { get; set; }

    /// <summary>
    /// Cod.causale contabile
    /// </summary>
    [Key]
    public short cb_causale { get; set; }

    /// <summary>
    /// Addebito spese per operazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cb_addspop { get; set; } = null!;

    /// <summary>
    /// Importo spesa operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cb_spesaop { get; set; }

    /// <summary>
    /// Avanti/indoetro valuta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cb_avaind { get; set; } = null!;

    /// <summary>
    /// Giorni valuta applicati
    /// </summary>
    public short cb_ggvalu { get; set; }

    /// <summary>
    /// Valuta fissa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cb_valfiss { get; set; } = null!;

    /// <summary>
    /// Importo bolli su operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cb_impboll { get; set; }

    [ForeignKey("cb_causale")]
    [InverseProperty("condbans")]
    public virtual tabcauc cb_causaleNavigation { get; set; } = null!;

    [ForeignKey("cb_codbanc, codditt")]
    [InverseProperty("condbans")]
    public virtual tabbanc tabbanc { get; set; } = null!;
}
