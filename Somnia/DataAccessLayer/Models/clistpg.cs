using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni Clienti/tipisottotipi pagamento
/// </summary>
[PrimaryKey("cts_conto", "cts_codstpg", "codditt")]
[Table("clistpg")]
public partial class clistpg
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cliente
    /// </summary>
    [Key]
    public int cts_conto { get; set; }

    /// <summary>
    /// Codice sottitipo Pagamento
    /// </summary>
    [Key]
    public short cts_codstpg { get; set; }

    /// <summary>
    /// tempo medio ritardo gg di ritardo inc/pag .
    /// </summary>
    public short cts_ggritmed { get; set; }
}
