using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_lista_conai")]
public partial class z_tpa_lista_conai
{
    [StringLength(20)]
    [Unicode(false)]
    public string? codice_distinta { get; set; }

    public double? qta { get; set; }
}
