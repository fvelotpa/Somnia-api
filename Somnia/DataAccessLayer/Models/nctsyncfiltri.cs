using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("nctsyncfiltri")]
public partial class nctsyncfiltri
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    public int sd_id { get; set; }

    /// <summary>
    /// Periodo sincronizzazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sd_periodo { get; set; } = null!;

    /// <summary>
    /// Versione CT nella quale è stata aggiunta la tabella
    /// </summary>
    public long sd_versione { get; set; }
}
