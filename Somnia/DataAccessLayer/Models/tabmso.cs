using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Motivi sospensione / chiusura di una opp. (CRM)
/// </summary>
[PrimaryKey("tb_codmsos", "codditt")]
public partial class tabmso
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Motivi sopspensione / chiusura di una opp. (CRM)
    /// </summary>
    [Key]
    public short tb_codmsos { get; set; }

    /// <summary>
    /// Descrizione Motivi sopspensione / chiusura di una opp. (CRM)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmsos { get; set; }
}
