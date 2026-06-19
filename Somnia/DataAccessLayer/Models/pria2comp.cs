using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "pac_progr", "pac_rigarg", "pac_datini")]
[Table("pria2comp")]
[Index("codditt", Name = "pria2comp_codditt")]
[Index("pac_datini", Name = "pria2comp_pn_datini")]
public partial class pria2comp
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo (num registrazione, indipendente dalla data di registrazione)
    /// </summary>
    [Key]
    [Column(TypeName = "money")]
    public decimal pac_progr { get; set; }

    /// <summary>
    /// riga all interno del progressivo (reg. bilancianti)
    /// </summary>
    [Key]
    public int pac_rigarg { get; set; }

    /// <summary>
    /// Dalla Data competenza econom.
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime pac_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pac_datfin { get; set; }

    /// <summary>
    /// Importo (in negativo i mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pac_importo { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pac_importoda { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pac_quant { get; set; }

    /// <summary>
    /// Quantità DA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pac_quantda { get; set; }
}
