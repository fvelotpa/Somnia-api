using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_documento_causale")]
public partial class z_tpa_documento_causale
{
    [StringLength(2)]
    [Unicode(false)]
    public string? codice_documento { get; set; }

    public int? causale_tbf { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_documento { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }
}
