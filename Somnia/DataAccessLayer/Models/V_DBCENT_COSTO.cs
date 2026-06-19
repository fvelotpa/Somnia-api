using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_DBCENT_COSTO
{
    [StringLength(18)]
    [Unicode(false)]
    public string lc_codart { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal lc_prezzo { get; set; }
}
