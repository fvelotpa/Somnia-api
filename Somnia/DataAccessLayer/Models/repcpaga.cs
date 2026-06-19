using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contropartite incasso per Punto Cassa – Forma di Pagamento
/// </summary>
[PrimaryKey("codditt", "pp_codpaga", "pp_codrepc")]
[Table("repcpaga")]
public partial class repcpaga
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Pagamento
    /// </summary>
    [Key]
    public short pp_codpaga { get; set; }

    /// <summary>
    /// Codice Punto Cassa
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string pp_codrepc { get; set; } = null!;

    /// <summary>
    /// Contropartita cassa contab. pagamento/incasso
    /// </summary>
    public int pp_contrinc { get; set; }
}
