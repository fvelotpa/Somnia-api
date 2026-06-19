using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Date ultime sincronizz. per macchina (CRM)
/// </summary>
[PrimaryKey("codmachine", "le_opnome", "codditt")]
public partial class crmult
{
    /// <summary>
    /// identificativo della macchina
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string codmachine { get; set; } = null!;

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data / ora ultimo aggiornamento (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime le_dtua { get; set; }

    /// <summary>
    /// nome operatore (gestito solo se opzione BSCRSYSNC\OPZIONI\TERMINALSERVER = -1 )
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string le_opnome { get; set; } = null!;

    /// <summary>
    /// Se S l&apos;ultima volta tutto bene, else (N) qualcosa ha dato problemi seri
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string le_ultok { get; set; } = null!;
}
