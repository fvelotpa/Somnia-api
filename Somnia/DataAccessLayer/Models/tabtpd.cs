using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class tabtpd
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo spedizione (Drop Shipping)
    /// </summary>
    public short tb_codtpds { get; set; }

    /// <summary>
    /// Descrizione tipo spedizione (Drop Shipping)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_destpds { get; set; }
}
