using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_diritti_spe")]
public partial class z_tpa_diritti_spe
{
    [StringLength(40)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? area_doc { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tipo_doc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? valore_diritto { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? descrizione { get; set; }
}
