using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_destdiv_sto
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int dd_conto { get; set; }

    public short dd_codzona { get; set; }

    public short dd_agente { get; set; }

    public short dd_agente2 { get; set; }

    public short dd_vett { get; set; }

    public short dd_vett2 { get; set; }

    [Unicode(false)]
    public string? dd_note { get; set; }

    public int dd_codlead { get; set; }

    public short dd_listino { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_coduffpa { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string dd_acuradi { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? dd_porto { get; set; }

    public short dd_agente3 { get; set; }

    public short dd_agente4 { get; set; }

    public short dd_agente5 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? dd_emailpec { get; set; }

    [StringLength(17)]
    [Unicode(false)]
    public string? dd_codeori { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? dd_contoweb { get; set; }

    public int dd_contoversweb { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? dd_coddestweb { get; set; }

    public int dd_versweb { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string dd_login { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string? dd_pwdlogin { get; set; }

    public int dd_przstpoff { get; set; }

    public int dd_przstpprev { get; set; }

    public int dd_przstpimp { get; set; }

    public int dd_przstpddte { get; set; }

    public int dd_tipoprzstpoff { get; set; }

    public int dd_tipoprzstpprev { get; set; }

    public int dd_tipoprzstpimp { get; set; }

    public int dd_tipoprzstpddte { get; set; }

    public int dd_codleaddest { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? dd_emailsdi { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_codnscol { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string dd_webvis { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string dd_obsoleto { get; set; } = null!;

    public int dd_codappa { get; set; }

    public int dd_coddest { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_nomdest { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? dd_inddest { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? dd_capdest { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_locdest { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? dd_prodest { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? dd_turno { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? dd_telef { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? dd_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? dd_pariva { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? dd_faxtlx { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? dd_email { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string dd_usaem { get; set; } = null!;

    [StringLength(128)]
    [Unicode(false)]
    public string? dd_nomdest2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? dd_stato { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? dd_codcomu { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? dd_codfisest { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_statofed { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? dd_latitud { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? dd_longitud { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? dd_estcodiso { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? dd_estpariva { get; set; }

    public int dd_codanag { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dd_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dd_datfin { get; set; }
}
