using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sottotipi  pagamento
/// </summary>
[Table("tabstpg")]
public partial class tabstpg
{
    /// <summary>
    /// Codice sottitipo Pagamento
    /// </summary>
    [Key]
    public short tb_codstpg { get; set; }

    /// <summary>
    /// Descrizione sottotipo Pagamento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desstpg { get; set; }

    /// <summary>
    /// Tipo Pagamento
    /// </summary>
    public short tb_tippaga { get; set; }

    /// <summary>
    /// gg. medi di ritardo incasso (0-999)
    /// </summary>
    public short tb_ggmedinc { get; set; }

    /// <summary>
    /// gg. medi di ritardo pagamento (0-999)
    /// </summary>
    public short tb_ggmedpag { get; set; }

    /// <summary>
    /// Predefinito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_predef { get; set; } = null!;
}
