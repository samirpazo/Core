<template>
	<div>
		<v-container>
			<v-row>
				<div class="col-md-12 col-sm-12">
					<v-card dense>
						<v-row style="margin: auto;">
							<v-col
								cols="6"
								lg="3"
								md="3"
								v-for="item in tunnels"
								:key="item.FtmID">
								<v-card
									class="mx-auto"
									outlined>
									<v-card-title class="justify-center">
										<b>{{item.FtmDescription}}</b>
									</v-card-title>
									<v-card-text class="text-center">
										{{'Capacidad Total: ' + item.FtmCapacity}}
										<br>
										{{'Capacidad Actual: ' + (item.FtmCapacity - item.PalletInside)}}
									</v-card-text>
									<v-card-actions class="justify-center">
										<v-btn
											fab
											@click="showDetail(item)"
											:color="item.PalletInside > 0 ? 'error':'info'"
											width="80"
											height="80"
										>
											<b><h1 style="font-size: 50px;">{{item.PalletInside}}</h1></b>
										</v-btn>
									</v-card-actions>
								</v-card>
							</v-col>
							
						</v-row>
					</v-card>
				</div>
			</v-row>
		</v-container>


		<v-dialog
			v-if="dialog"
			v-model="dialog"
			fullscreen
			hide-overlay
			transition="dialog-bottom-transition"
			persistent>
			<enter-tunnel-detail @closeDetail="closeDetail" :tunnel="tunnel" :TypeMaturation="TypeMaturation" ref="coolingTunnelDetail"></enter-tunnel-detail>
		</v-dialog>	
		

	</div>
</template>

<script>
	import _sTunnelMaturationService from "@/services/FrozenProduction/TunnelMadurationService";
	import EnterTunnelDetail from './EnterTunnelDetail.vue';
	export default {
  		components: { EnterTunnelDetail },
		data() {
			return {
				tunnels: [],
				dialog: false,
				tunnel: {},
				TypeMaturation: 1
			}
		},

		methods: {
			showDetail(item) {
				this.dialog = true;
				this.tunnel = item;
			},

			closeDetail()
			{
				this.initialize()
				this.dialog = false;
			},

			initialize(){
				let filter = {
					FtmID: 0,
					Search: ''
				}
				_sTunnelMaturationService.list(filter, this.$fun.getUserID())
				.then((resp) => {
					if(resp.status == 200)
					{
						this.tunnels = resp.data;

						console.log("tuneles",this.tunnels);
					}
				});
			}
		},

		created () {
			this.initialize()
		},
	}
</script>